namespace ThreadLearning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var currentThread = Thread.CurrentThread;
            Console.WriteLine("线程标识：" + currentThread.Name);
            Console.WriteLine("当前地域：" + currentThread.CurrentCulture.Name);
            Console.WriteLine("线程执行状态：" + currentThread.IsAlive);
            Console.WriteLine("是否为后台线程：" + currentThread.IsBackground);
            Console.WriteLine("是否为线程池线程：" + currentThread.IsThreadPoolThread);
        }
    }
}
