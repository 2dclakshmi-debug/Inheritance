using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    class Branch
    {
        int bid;
        string branchname;
        string branchadd;
        public Branch(int bid,string branchname,string branchadd)
        {
            this.bid = bid;
            this.branchname = branchname;
            this.branchadd = branchadd;
        }
        public void BranchDisplay()
        {
            Console.WriteLine("Branch id : " + bid);
            Console.WriteLine("Branch name : " + branchname);
            Console.WriteLine("Branch address : " + branchadd);
        }
    }
    class Student:Branch
    {
        int sid;
        string sname;
        string scollege;
        public Student(int sid,string sname,string scollege):base(11,"fghhjk","ameerpet")
        {
            this.sid = sid;
            this.sname = sname;
            this.scollege = scollege;

        }
        public void StudentDisplay()
        {
            Console.WriteLine("Student id : " + sid);
            Console.WriteLine("Student name : " + sname);
            Console.WriteLine("Student college : "+scollege);
            base.BranchDisplay();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student std = new Student(111, "Ravi", "RajaCollege");
            std.StudentDisplay();
        }
    }
}
