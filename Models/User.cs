using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PonyvilleSchool2._0.Models
{
    public class User
    {
        public int? id { get; set; } //ID пользователя
        public string name { get; set; } = ""; //Имя пользователя
        public string role { get; set; } = ""; //Роль пользователя (ученик/администратор)
        public string avatar { get; set; } = ""; //Аватар пользователя
        public int? level { get; set; } //Уровень пользователя
        public int available; //Кол-во доступных заданий
    }
}
