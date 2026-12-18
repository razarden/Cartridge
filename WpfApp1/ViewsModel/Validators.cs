using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.View;

namespace WpfApp1.ViewsModel
{
    public static class Validators
    {
        public static string IsValidReg(string name, string pass, string repeatpass, string mail) 
        {

            int score = 0;
            if (string.IsNullOrWhiteSpace(name) || name == "Имя пользователя" || string.IsNullOrWhiteSpace(mail) || mail == "Электронная почта" ||
            string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(repeatpass)) 
            {
                return "Не заполнены все поля для регистрации!";
            }

            if (pass != repeatpass)
            {
                return "Пароли не совпадают!";
            }
            return "";
        }
    }
}
