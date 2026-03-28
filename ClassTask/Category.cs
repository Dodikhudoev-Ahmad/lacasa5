using System;
using Microsoft.VisualBasic.FileIO;

namespace ClassTask
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public void CreateCategory(string name)
        {
            Name = name;
        }
        public void GetCategories(List<Category> categories, Category category1)
        {
            foreach (var category in categories)
            {
                if (category == category1)
                {
                    Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, CreatedAt: {category.CreatedAt}");
                    return;
                }
            }
        }
        public void GetCategoryById(List<Category> categories, int id)
        {
            foreach (var category in categories)
            {
                if (category.Id == id)
                {
                    Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, CreatedAt: {category.CreatedAt}");
                    return;
                }
            }
        }
        public void GetCategoryByName(List<Category> categories, string name)
        {
            foreach (var category in categories)
            {
                if (category.Name == name)
                {
                    Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, CreatedAt: {category.CreatedAt}");
                }
            }
        }
        public void GetCategoryByDate(List<Category> categories, DateTime date)
        {
            foreach (var category in categories)
            {
                if (category.CreatedAt == date)
                {
                    Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, CreatedAt: {category.CreatedAt}");
                }
            }
        }
        public void DeleteCategory(List<Category> categories, int id)
        {
            foreach (var category in categories)
            {
                if (category.Id == id)
                {
                    categories.Remove(category);
                    return;
                }
            }
        }
    }
}