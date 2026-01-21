using System;
using System.Collections.Generic;
using System.Text;
using GenericTask.Exceptions;
namespace GenericTask
{
    internal class Human
    {
        private string _name;
        private string _surname;
        private int _age;
        public Human (string name ,string surname,int age)
        {
            this._name = name;
            this._surname = surname;
            this._age = age;
        }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get { return _age; } set {
                if (_age <= 0)
                {
                      throw new AgeException("Yash 0 dan kichik yoki teng bolmasligi kerak");
                }
              _age = value;

            } }
    }
}
