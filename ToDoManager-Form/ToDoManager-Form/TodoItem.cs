using System;

namespace TodoApp
{
    /// <summary>
    /// 1件分のToDoを表すクラス
    /// </summary>
    public class TodoItem
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; }

        public override string ToString()
        {
            return $"{Title} - {(IsCompleted ? "完了" : "未完了")} ({DueDate:yyyy/MM/dd})";
        }
    }
}
