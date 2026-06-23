using Students.DBModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Students.Classes
{
    internal class ConnectionClass
    {
        public static StudentsEntities1 connect = new StudentsEntities1();
    }
}
