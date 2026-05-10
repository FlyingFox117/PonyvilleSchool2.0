using BCrypt.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PonyvilleSchool2._0.Models;
using PonyvilleSchool2._0.Models.Administrator;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;

namespace PonyvilleSchool2._0.Services
{
    public class SupabaseClient
    {
        private readonly RestClient client;

        private static readonly string BaseURL = "https://phntjkxxmszbsvfnlvnh.supabase.co";
        private static readonly string APIkey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InBobnRqa3h4bXN6YnN2Zm5sdm5oIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjM2NjgzMDAsImV4cCI6MjA3OTI0NDMwMH0.TGM-bcU1-5Xwztdj0zL_gahoTI-XanCIlvz032fAlu8";
        public SupabaseClient()
        {
            client = new RestClient(BaseURL); //Инициализация клиента RestRequest
        } //Инициализация клиента SupabaseClient

        private static RestRequest CreateRequest(string endpoint, Method method = Method.Post) //Структура запроса к Supabase
        {
            var request = new RestRequest(endpoint, method);
            request.AddHeader("apikey", APIkey);
            request.AddHeader("Authorization", $"Bearer {APIkey}");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Prefer", "return=minimal");
            return request;
        }
        public async Task<bool> AuthenticateUser(string p_login, string p_password) //Авторизация
        {
            var request = CreateRequest("/rest/v1/rpc/auth_user"); //Путь к функции 
            request.AddJsonBody(new { p_login, p_password }); //Добавление тела запроса
            var response = await client.ExecuteAsync(request); //Ответ от серверной части

            var rawJson = JObject.Parse(response.Content);
            //Преобразование полученного необработанного json в JObject программы

            if (rawJson["id"] != null && rawJson["id"].Type != JTokenType.Null) //Проверка полученного ID
            {
                AppState.Instance.CurrentUser = rawJson.ToObject<User>(); //Создание пользователя
                if (AppState.Instance.CurrentUser.available == null)
                //Если Supabase в available возвращает - null, пользователь новый
                {
                    AppState.Instance.CurrentUser.available =-1; //Открываем ему доступ к заданиям
                }
                return true; //Запуск форм
            }
            else
            {
                return false; //Ошибка
            }
        }
        public async Task<bool> RegisterUser(string p_login, string p_password, string p_name)  //Регистрация
        {
            var request = CreateRequest("/rest/v1/rpc/register_user");
            request.AddJsonBody(new
            {
                p_login,
                p_password,
                p_name
            });
            var response = await client.ExecuteAsync(request);

            var raw = JObject.Parse(response.Content);

            if (response.IsSuccessful)
            {
                if (raw["success"]?.Value<bool>() ?? false)
                {
                    return true;
                }
            }
            return false;
        }
        public async Task<bool> CheckToken(string p_token) //Проверка действительности токена
        {
            var request = CreateRequest("/rest/v1/rpc/check_token");
            request.AddJsonBody(new
            { p_token });
            var response = await client.ExecuteAsync(request);
            try
            {
                var rawJson = JObject.Parse(response.Content);
                if (rawJson["id"] != null && rawJson["id"].Type != JTokenType.Null)
                {
                    //Logger.SupabaseLog("check_token с данными (" + token + ")",
                    //   response.IsSuccessful,
                    //   response.ErrorMessage,
                    //   response.Content);
                    AppState.Instance.CurrentUser = rawJson.ToObject<User>();
                    if (AppState.Instance.CurrentUser.available == null)
                    {
                        AppState.Instance.CurrentUser.available = 2;
                    }
                    return true;
                }
                else
                {
                    //Logger.SupabaseLog("check_token с данными (" + token + ")",
                    //    response.IsSuccessful, response.ErrorMessage, response.Content);
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Не удалось войти в аккаунт. Авторизируйтесь снова", "Ой!");
                return false;
            }        
        }
        public async Task<bool> CreateToken(Guid token, int? user_id) //Создание токена для автоматической авторизации
        {
            var request = CreateRequest("/rest/v1/rpc/create_token");
            request.AddJsonBody(new
            {
                p_token = token,
                p_user_id = user_id
            });
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessful)
            {
                //Logger.SupabaseLog("create_token с данными (" + token + ", " + user_id + ")",
                //    response.IsSuccessful, response.ErrorMessage, response.Content);
                return true;
            }
            else
            {
                //Logger.SupabaseLog("create_token с данными (" + token + ", " + user_id + ")",
                //    response.IsSuccessful, response.ErrorMessage, response.Content);
                return false;
            }
        }
        public async Task<bool> DeleteToken(string token) //Удаление токена для автоматической авторизации
        {
            var request = CreateRequest("/rest/v1/rpc/delete_token");
            request.AddJsonBody(new
            {
                p_token = token
            });
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessful)
            {
                //Logger.SupabaseLog("delete_token с данными (" + token + ")",
                //    response.IsSuccessful, response.ErrorMessage, response.Content);
                return true;
            }
            else
            {
                //Logger.SupabaseLog("delete_token с данными (" + token + ")",
                //    response.IsSuccessful, response.ErrorMessage, response.Content);
                return false;
            }
        }
        public async Task<List<Course>> GetCoursesData(int? p_user_id) //Полученые доступных курсов с прогрессом пользователя
        {
            var request = CreateRequest("/rest/v1/rpc/get_courses_data");
            request.AddJsonBody(new { p_user_id });
            var response = await client.ExecuteAsync(request);

            try
            {
                var courses = JsonConvert.DeserializeObject<List<Course>>(response.Content);
                return courses;
            }
            catch
            {
                MessageBox.Show("Курсы не найдены!", "Курсы");
                return null;
            }
        }
        public async Task<List<CourseTask>> GetTasksData(int p_course_id, int? p_user_id) //Получение заданий выбранного курса с результатами пользователя
        {
            var request = CreateRequest("/rest/v1/rpc/get_tasks_data");
            request.AddJsonBody(new { p_course_id, p_user_id });
            var response = await client.ExecuteAsync(request);

            try
            {
                var questions = JsonConvert.DeserializeObject<List<CourseTask>>(response.Content);
                return questions;
            }
            catch
            {
                MessageBox.Show("Задания не найдены!", "Задания");
                return null;
            }
        }
        public async Task<(string type, string content)> GetBlockData(int p_id) //Получение данных блока
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var request = CreateRequest("/rest/v1/rpc/get_block_data");
                    request.AddJsonBody(new { p_id });

                    var response = await client.ExecuteAsync(request);

                    var arr = JsonConvert.DeserializeObject<List<BlockResponse>>(response.Content);
                    var block = arr.First();

                    return (block.type, block.content.ToString());
                }
                catch
                {
                    if (attempt == 3)
                    throw;

                    await Task.Delay(700); //Задержка перед повтором
                }
            }

            return (null, null);
        }
        public async Task<(int completed_tasks, int total_tasks)> GetCourseData(int? p_user_id, int p_course_id) //Обновление данных курса
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var request = CreateRequest("/rest/v1/rpc/get_course_data");
                    request.AddJsonBody(new { p_user_id, p_course_id });

                    var response = await client.ExecuteAsync(request);
                    var arr = JsonConvert.DeserializeObject<List<CourseProgress>>(response.Content);
                    var course = arr.First();

                    return (course.completed_tasks, course.total_tasks);
                }
                catch
                {
                    if (attempt == 3)
                        throw;

                    await Task.Delay(700); //Задержка перед повтором
                }
            }

            return (0, 0);
        }
        public async Task<bool> SubmitResult(int? p_user_id, int p_task_id, int p_score, int p_course_id)
        {
            var request = CreateRequest("/rest/v1/rpc/submit_result");
            request.AddJsonBody(new
            {
                p_user_id,
                p_task_id,
                p_score,
                p_course_id
            });
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessful)
            {            
                return true;
            }
            else
            {               
                return false;
            }
        } //Отправка результата в базу данных
        public async Task<List<CourseAnalytics>> GetCourseAnalytics() //Полученые доступных курсов с прогрессом пользователя
        {
            var request = CreateRequest("/rest/v1/rpc/get_courses_analytics");
            var response = await client.ExecuteAsync(request);

            try
            {
                var courses = JsonConvert.DeserializeObject<List<CourseAnalytics>>(response.Content);
                return courses;
            }
            catch
            {
                MessageBox.Show("Курсы не найдены!", "Курсы");
                return null;
            }
        }
        public async Task<List<UserStat>> GetUsersStats() //Полученые доступных курсов с прогрессом пользователя
        {
            var request = CreateRequest("/rest/v1/rpc/get_users_stats");
            var response = await client.ExecuteAsync(request);

            try
            {
                var users = JsonConvert.DeserializeObject<List<UserStat>>(response.Content);
                return users;
            }
            catch
            {
                MessageBox.Show("Курсы не найдены!", "Курсы");
                return null;
            }
        }
        private class BlockResponse
        {
            public string type { get; set; }
            public object content { get; set; }
        }
        private class CourseProgress
        {
            public int completed_tasks { get; set; }
            public int total_tasks { get; set; }
        }
    }
}
