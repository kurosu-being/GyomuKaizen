using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace TodoApp
{
    /// <summary>
    /// ToDoリストの管理・保存・読込を行うクラス
    /// </summary>
    public class TodoManager
    {
        public List<TodoItem> Items { get; private set; } = new List<TodoItem>();

        public void Add(TodoItem item)
        {
            Items.Add(item);
        }

        public void Remove(TodoItem item)
        {
            Items.Remove(item);
        }

        public IEnumerable<TodoItem> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return Items;
            return Items.Where(t =>
                (!string.IsNullOrEmpty(t.Title) && t.Title.Contains(keyword)) ||
                (!string.IsNullOrEmpty(t.Description) && t.Description.Contains(keyword)));
        }

        public IEnumerable<TodoItem> SortByDate()
        {
            return Items.OrderBy(t => t.DueDate);
        }

        public void SaveToXml(string path)
        {
            var serializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var fs = new FileStream(path, FileMode.Create))
            {
                serializer.Serialize(fs, Items);
            }
        }

        public void LoadFromXml(string path)
        {
            if (!File.Exists(path)) return;
            var serializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var fs = new FileStream(path, FileMode.Open))
            {
                Items = (List<TodoItem>)serializer.Deserialize(fs);
            }
        }
    }
}
