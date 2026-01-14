using System.Threading.Channels;

namespace ChannelProgramming
{
    record Message(int id, string content);

    internal class Program
    {
        static Channel<Message> channel = Channel.CreateUnbounded<Message>(
            new UnboundedChannelOptions() { }
        );

        static async Task Main(string[] args)
        {
            //此时已开始消费
            var consumers = new[]
            {
                ConsumeMessageAsync(channel.Reader, "消费者1"),
                ConsumeMessageAsync(channel.Reader, "消费者2"),
                ConsumeMessageAsync(channel.Reader, "消费者3"),
                ConsumeMessageAsync(channel.Reader, "消费者4"),
            };

            //开始生产
            var task1 = CreateMessageAsync(channel.Writer, "生产者1");

            //开始生产
            await Task.WhenAll(task1);
            Console.WriteLine($"生产完了！！！！！！");

            //生产完后，通知消费者不再有数据
            channel.Writer.Complete();

            //  等消费者全部退出
            await Task.WhenAll(consumers);
            Console.WriteLine("所有消费者已退出");
            Console.ReadKey();
        }

        static async Task CreateMessageAsync(ChannelWriter<Message> writer, string createName)
        {
            for (int i = 0; i < 30; i++)
            {
                await writer.WriteAsync(new Message(i, $"{createName}数据"));
                Console.WriteLine($"{createName}生产了ID为{i}的数据");
                await Task.Delay(100);
            }
        }

        static async Task ConsumeMessageAsync(ChannelReader<Message> reader, string consumerName)
        {
            try
            {
                while (true)
                {
                    Message meesage = await reader.ReadAsync();
                    Console.WriteLine(
                        $"正在消费：{consumerName}处理了了ID为:{meesage.id}的{meesage}************"
                    );
                    await Task.Delay(2000);
                }
            }
            catch (ChannelClosedException)
            {
                Console.WriteLine($"{consumerName}已经消费完了！");
            }
        }
    }
}
