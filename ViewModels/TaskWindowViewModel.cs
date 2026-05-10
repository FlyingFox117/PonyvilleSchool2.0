using PonyvilleSchool2._0.Core;
using PonyvilleSchool2._0.Models;
using PonyvilleSchool2._0.Services;
using PonyvilleSchool2._0.Views;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;

namespace PonyvilleSchool2._0.ViewModels
{
    internal class TaskWindowViewModel : ViewModelBase
    {
        private readonly Queue<int> _blockQueue = new(); //Очередь блоков заданий
        private BlockBase _currentBlock; //Текущий блок задания
        private DispatcherTimer _globalTimer; //Таймер, считающий время выполнения задания
        public bool IsLastBlock =>
           _blockQueue.Count == 0; //Проверка на последний блок в задании
        public BlockBase CurrentBlock
        {
            get => _currentBlock;
            set
            {
                _currentBlock = value; OnPropertyChanged();
                OnPropertyChanged(nameof(IsLastBlock));
            }
        } //Текущий блок
        public Action CloseWindowAction { get; set; } //Закрытие окна

        private readonly int _taskId; //ID задания
        private readonly int _courseId; //ID курса

        private bool _isScoreAnimating;
        public bool IsScoreAnimating
        {
            get => _isScoreAnimating;
            set { _isScoreAnimating = value; OnPropertyChanged(); }
        } //Анимация очков
        public bool IsTimerRunning => CurrentBlock?.IsTimerActive == true;
        public bool IsLoadingBlock; //Загрузка блока
        private int _totalSeconds; //Секунды
        public string TotalTime //Общее время выполнения
        {
            get
            {
                var ts = TimeSpan.FromSeconds(_totalSeconds);
                return $"{ts.Minutes}:{ts.Seconds:D2}";
            }
        }
        private int _totalScore; //Результат
        public int TotalScore //Подсчёт результата
        {
            get => _totalScore;
            set { _totalScore = value;
                OnPropertyChanged();
                TriggerScoreAnimation();
            }
        }
        public Brush HeaderColor { get; } //Цвет шапки задания
        public string TaskTitle { get; } //Название задания
        public string CourseScore { get; } //Картинка очков курса

        //Ниже - конструктор и методы полного цикла запуска задания от начала до завершения
        public TaskWindowViewModel(CourseTask task, string color, int courseId, string score) //1. Конструктор
        {
            TaskTitle = task.title;
            _taskId = task.id;
            _courseId = courseId;
            CourseScore = score;
            HeaderColor = (Brush)new BrushConverter()
            .ConvertFromString(color);
            //Разделения списка блоков на очередь
            foreach (var id in task.blocks.Split('-').Select(int.Parse))
                _blockQueue.Enqueue(id);

            _ = Initialize();
            StartGlobalTimer();
        }
        private void StartGlobalTimer() //2. Запуск таймера прохождения
        {
            _globalTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _globalTimer.Tick += (_, __) =>
            {
                _totalSeconds++;
                OnPropertyChanged(nameof(TotalTime));
            };
        }
        private async Task Initialize() //3. Инициализация первого блока
        {
            await LoadNextBlock();
        }
        private async Task LoadNextBlock() //4. Загрузка следующего блока
        {
            if (IsLoadingBlock) return;
            IsLoadingBlock = true;

            try
            {
                if (_blockQueue.Count == 0) //Если блок был последним - завершение задания
                {
                    await FinishTaskAsync();
                    return;
                }
                AppState.Instance.SoundService.PlaySound("continue");
                int id = _blockQueue.Dequeue(); //id - первый в очереди

                var (type, content) =
                    await AppState.Instance.Supabase.GetBlockData(id); //метод - Запрос к Supabase

                var newBlock = BlockFactory.Create(type, content);

                if (CurrentBlock != null) //Отписка от предыдущего блока
                {
                    CurrentBlock.TaskFinished -= OnBlockFinished;
                }
                CurrentBlock = newBlock;
                CurrentBlock.TaskFinished += OnBlockFinished;
                OnPropertyChanged(nameof(IsTimerRunning));
                if (IsTimerRunning)
                {
                    _globalTimer.Start(); //Старт таймера
                }
                else
                    _globalTimer.Stop(); //Остановка таймера
            }
            finally
            {
                IsLoadingBlock = false;
            }
        }
        private async void OnBlockFinished() //5. Завершение блока
        {
            if (IsLoadingBlock) 
                return;
            TotalScore += CurrentBlock.GetScore();
            await LoadNextBlock();
        }
        private async void TriggerScoreAnimation() //6. Запуск анимации очков
        {
            IsScoreAnimating = true;
            await Task.Delay(400);
            IsScoreAnimating = false;
        }
        private async Task FinishTaskAsync() //7. Завершение задания
        {
            _globalTimer.Stop();

            await AppState.Instance.Supabase.SubmitResult(
                AppState.Instance.CurrentUser.id,
                _taskId,
                TotalScore,
                _courseId);
            AppState.Instance.SoundService.PlaySound("taskend");
            MessageBox.Show(
                $"Задание завершено!\nОчки: {TotalScore}\nВремя: {TotalTime}");

            AppState.Instance.CurrentUser.available -= 1;
            AppState.Instance.LastCompletedScore = TotalScore;

            AppState.Instance.RaiseTaskCompleted();
            ((TaskWindow)Application.Current.Windows
            .OfType<TaskWindow>()
            .First()).ForceClose();
        }

        public RelayCommand NextBlockCommand => new RelayCommand(_ =>
        {
            CurrentBlock.OnNext();
        }); //Обработчик запуска следующего блока
        public RelayCommand ExitCommand => new RelayCommand(_ =>
        {
            CloseWindowAction?.Invoke();
        }); //Обработчик выхода из окна задания
    }
}
