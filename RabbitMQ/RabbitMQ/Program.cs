// See https://aka.ms/new-console-template for more information

using Newtonsoft.Json;
using RabbitMQ;
using RabbitMQ.Client;
using System.Text;

Console.WriteLine("Hello, World!");
var factory = new ConnectionFactory { Uri = new Uri("amqp://guest:guest@localhost:5672") };
var connection =factory.CreateConnection();
 var channel = connection.CreateModel();
DirectExchangePublisher.Publish(channel);
