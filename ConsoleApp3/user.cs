using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class user
    {
       
            private static int _idCounter = 0;
            private int _id;
            private string _fullname;
            private string _email;
            private string _password;
            private int _age;

            public int Id
            {
                get { return _id; }
            }

            public string Fullname
            {
                get { return _fullname; }
                set { _fullname = value; }
            }

            public string Email
            {
                get { return _email; }
                set { _email = value; }
            }

            public string Password
            {
                get { return _password; }
                set
                {
                    if (PasswordChecker(value))
                    {
                        _password = value;
                    }
                    else
                    {
                        throw new Exception("Şifrə şərtlərə uyğun deyil!");
                    }
                }
            }

            public int Age
            {
                get { return _age; }
                set { _age = value; }
            }

            public user(string fullname, string email, string password)
            {
                _idCounter++;
                _id = _idCounter;

                Fullname = fullname;
                Email = email;
                Password = password;
            }

            public bool PasswordChecker(string password)
            {
                if (password.Length < 8)
                    return false;

                bool hasUpper = false;
                bool hasLower = false;
                bool hasDigit = false;

                foreach (char c in password)
                {
                    if (char.IsUpper(c)) hasUpper = true;
                    else if (char.IsLower(c)) hasLower = true;
                    else if (char.IsDigit(c)) hasDigit = true;
                }

                return hasUpper && hasLower && hasDigit;
            }

            public string GetInfo()
            {
                return $"ID: {Id} | Fullname: {Fullname} | Email: {Email}";
            }
        }
    }

