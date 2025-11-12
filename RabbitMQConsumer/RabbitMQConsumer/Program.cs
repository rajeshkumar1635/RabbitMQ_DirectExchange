// See https://aka.ms/new-console-template for more information
using RabbitMQ.Client;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json.Serialization;
using RabbitMQConsumer;

Console.WriteLine("Hello, World!");
var factory = new ConnectionFactory { Uri = new Uri("amqp://guest:guest@localhost:5672") };
using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();
DirectExchangeConsumer.Consume(channel);
