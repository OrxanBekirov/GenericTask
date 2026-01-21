using System;
using System.Collections.Generic;
using System.Text;

namespace GenericTask.Exceptions
{
    public class AgeException:Exception
    {
        public  AgeException (string message) : base(message)
        {
               
        }
       
    }
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
