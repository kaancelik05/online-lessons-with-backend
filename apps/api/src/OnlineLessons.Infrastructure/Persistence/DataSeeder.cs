using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineLessons.Domain.Entities;
using OnlineLessons.Domain.Enums;

namespace OnlineLessons.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<OnlineLessonsDbContext>();

        await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        if (await context.Courses.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var englishCourse = Course.Create(
            "İngilizce Temelleri",
            "Başlangıç seviyesindeki öğrenciler için günlük İngilizce konuşma ve gramer temelleri.",
            "Jane Smith",
            480,
            CourseDifficulty.Beginner);

        var englishModule1 = englishCourse.AddModule("Günlük Konuşmalar", 1);
        englishModule1.AddLesson("Tanışma ve Selamlaşma", 1, TimeSpan.FromMinutes(30));
        englishModule1.AddLesson("Yön Sorma", 2, TimeSpan.FromMinutes(35));

        var englishModule2 = englishCourse.AddModule("Temel Gramer", 2);
        englishModule2.AddLesson("Present Simple", 1, TimeSpan.FromMinutes(40));
        englishModule2.AddLesson("Past Simple", 2, TimeSpan.FromMinutes(45));

        var spanishCourse = Course.Create(
            "İspanyolca Orta Seviye",
            "İspanyolca konuşma becerilerini güçlendirmek isteyenler için diyalog odaklı dersler.",
            "Carlos Rodriguez",
            520,
            CourseDifficulty.Intermediate);

        var spanishModule1 = spanishCourse.AddModule("Gündelik Diyaloglar", 1);
        spanishModule1.AddLesson("Restoranda Sipariş", 1, TimeSpan.FromMinutes(35));
        spanishModule1.AddLesson("Seyahat Planlama", 2, TimeSpan.FromMinutes(40));

        var japaneseCourse = Course.Create(
            "Japonca İleri Seviye",
            "JLPT N2 seviyesine hazırlık için ileri gramer ve okuma dersleri.",
            "Ayumi Tanaka",
            600,
            CourseDifficulty.Advanced);

        var japaneseModule1 = japaneseCourse.AddModule("İleri Gramer", 1);
        japaneseModule1.AddLesson("Koşullu Yapılar", 1, TimeSpan.FromMinutes(45));
        japaneseModule1.AddLesson("Edilgen ve Ettirgen Yapılar", 2, TimeSpan.FromMinutes(50));

        var japaneseModule2 = japaneseCourse.AddModule("Okuma Anlama", 2);
        japaneseModule2.AddLesson("Gazete Makaleleri", 1, TimeSpan.FromMinutes(55));
        japaneseModule2.AddLesson("Edebî Metinler", 2, TimeSpan.FromMinutes(60));

        context.Courses.AddRange(englishCourse, spanishCourse, japaneseCourse);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
