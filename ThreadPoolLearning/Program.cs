namespace ThreadPoolLearning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 向线程池提交任务
            for (int i = 0; i < 10; i++)
            {
                ThreadPool.QueueUserWorkItem(MyThreadPoolMethod, i);
            }
            Console.WriteLine("主线程继续执行其他任务");
            // 主线程休眠，确保线程池任务有时间执行
            Thread.Sleep(5000);
            Console.WriteLine("线程池任务执行结束");
        }

        static void MyThreadPoolMethod(object state)
        {
            int index = (int)state;
            Console.WriteLine($"线程池线程 {index} 开始执行");
            // 模拟短小任务
            Thread.Sleep(2000);
            Console.WriteLine($"线程池线程 {index} 执行结束");
        }
    }
}
