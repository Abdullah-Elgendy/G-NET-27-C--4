namespace G_NET_27_C__4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question: 1
            //Question 01 : A junior developer wrote this code to build a
            //comma - separated list of 5,000 product IDs: 
            //string productList = "";
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productList += "PROD-" + i + ",";
            //}
            //Tasks:
            //(a)Explain why this code is inefficient.Reference what happens in
            //memory.
            //(b) Rewrite this code using StringBuilder to be more efficient.
            //(c) Add timing code(using Stopwatch) to both versions and report
            //the time difference.
            //======================================================================================

            //This code is inefficient because strings in C# are immutable, meaning that every time you concatenate a string, a new string object is created in memory.
            //This leads to increased memory usage and slower performance as the number of concatenations increases.

            //Code rewritten using StringBuilder + Stopwatch time comparison:
            //var watch01 = System.Diagnostics.Stopwatch.StartNew();
            //StringBuilder productListSB = new StringBuilder("");
            //watch01.Start();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productListSB.Append("PROD-" + i + ",");
            //}
            //watch01.Stop();
            //Console.WriteLine("StringBuilder Time: " + watch01.ElapsedMilliseconds + " ms");

            //var watch02 = System.Diagnostics.Stopwatch.StartNew();
            //string productList = "";
            //watch02.Start();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productList += "PROD-" + i + ",";
            //}
            //watch02.Stop();
            //Console.WriteLine("String Time: " + watch02.ElapsedMilliseconds + " ms");

            //StringBuilder takes little to no time to execute, while the string concatenation takes significantly more time
            #endregion
        }
    }
}
