using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1._2__APDP_
{
    public abstract class Figure
    {
        // Abstract method: mỗi lớp con phải override
        public abstract double Area();

        // Virtual method: có thể override hoặc dùng mặc định
        public virtual string Info()
        {
            return "This is a geometric figure.";
        }

        // Override ToString để hiển thị thông tin
        public override string ToString()
        {
            return Info() + $" Area = {Area()}";
        }
    }
}
