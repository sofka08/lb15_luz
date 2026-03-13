using System;

namespace lb15_luz
{
    public class Book
    {
        // Поля по умолчанию
        public string title = "Неизвестно";
        public int pages;

        // Метод для вывода информации
        public string GetInfo()
        {
            // Возвращаем строку именно в том формате, который просили в задании
            return $"Книга: {title}, страниц: {pages}";
        }
    }
}
