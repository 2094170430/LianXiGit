using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 力扣探险第11题
{
    public class Solution
    {
        public int CountStudents(int[] students, int[] sandwiches)
        {
            // 统计喜欢圆形(0)和方形(1)的学生数量
            int[] count = new int[2];
            foreach (int s in students)
            {
                count[s]++;
            }

            for (int i = 0; i < sandwiches.Length; i++)
            {
                int type = sandwiches[i];

                // 如果还有学生喜欢当前栈顶三明治，就让他拿走
                if (count[type] > 0)
                {
                    count[type]--;
                }
                else
                {
                    // 没有学生喜欢栈顶三明治，剩下的学生都吃不到
                    return students.Length - i;
                }
            }

            // 所有三明治都被拿走
            return 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
