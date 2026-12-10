using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using TodoManager_ThreeLayer_Final;


namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoServiceTests
    {
        private string filePath;
        private TodoService service;

        [SetUp]
        public void Setup()
        {
            filePath = "test-todo.json";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            FileStorage fileStorage = new FileStorage(filePath);
            service = new TodoService(fileStorage);
        }

        [Test]
        public void Add_WhenDataValid_AddTodos()
        {
            service.Add("Първа задача", "математика", DateTime.Today.AddDays(1));
            service.Add("Втора задача", "математика", DateTime.Today.AddDays(1));
            var todos = service.GetAll();
            Assert.That(todos.Count, Is.EqualTo(2));
            Assert.That(todos[1].Title, Is.EqualTo("Втора задача"));
            Assert.That(todos[0].Id, Is.EqualTo(1));
        }
    }
}
