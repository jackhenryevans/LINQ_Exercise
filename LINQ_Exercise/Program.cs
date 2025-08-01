using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Exercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var posts = Linq_Exercise.PostRepository.GetSamplePosts();

            // 1. Count the total number of posts
            int totalPosts = posts.Count;
            Console.WriteLine($"Total number of posts: {totalPosts}");

            // 2. Find the post with the most likes
            var mostLikedPost = posts.OrderByDescending(p => p.Likes).FirstOrDefault();
            Console.WriteLine("\nPost with the most likes:");
            Console.WriteLine(mostLikedPost);

            // 3. List all posts containing the word "morning" (case-insensitive)
            var morningPosts = posts
                .Where(p => p.Content.IndexOf("morning", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
            Console.WriteLine("\nPosts containing the word 'morning':");
            foreach (var post in morningPosts)
            {
                Console.WriteLine(post);
            }

            // 4. Calculate the average number of likes per post
            double averageLikes = posts.Average(p => p.Likes);
            Console.WriteLine($"\nAverage number of likes per post: {averageLikes:F2}");

            // 5. Display the top 3 most liked posts in descending order
            var top3Posts = posts.OrderByDescending(p => p.Likes).Take(3).ToList();
            Console.WriteLine("\nTop 3 most liked posts:");
            foreach (var post in top3Posts)
            {
                Console.WriteLine(post);
            }
        }
    }
}
