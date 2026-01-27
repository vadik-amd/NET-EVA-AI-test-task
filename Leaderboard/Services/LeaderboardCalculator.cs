using Leaderboard.Models;

// ReSharper disable once InvalidXmlDocComment
/**
 * ТРЕБОВАНИЕ:
 *
 * Необходимо реализовать функцию CalculatePlaces.
 * Функция распределяет места пользователей, учитывая ограничения для получения первых мест и набранные пользователями очки.
 * Подробное ТЗ смотреть в readme.txt
 */

/**
 * ТЕХНИЧЕСКИЕ ОГРАНИЧЕНИЯ:
 *
 * количество очков это всегда целое положительное число
 * FirstPlaceMinScore > SecondPlaceMinScore > ThirdPlaceMinScore > 0
 * в конкурсе участвует от 1 до 100 пользователей
 * 2 пользователя не могут набрать одинаковое количество баллов (разные баллы у пользователей гарантируются бизнес-логикой, не стоит усложнять алгоритм)
 * нет ограничений на скорость работы функции и потребляемую ей память
 * при реализации функции разрешается использование любых библиотек, любого стиля написания кода
 * в функцию передаются только валидные данные, которые соответствуют предыдущим ограничениям (проверять это в функции не нужно)
 */

/**
 * ВХОДНЫЕ ДАННЫЕ:
 *
 * usersWithScores - это список пользователей и заработанные каждым из них очки,
 * это неотсортированный массив вида [{userId: "id1", score: score1}, ... , {userId: "idn", score: scoreN}], где score1 ... scoreN различные положительные целые числа, id1 ... idN произвольные неповторяющиеся идентификаторы
 *
 * leaderboardMinScores - это значения минимального количества очков для первых 3 мест
 * это объект вида { FirstPlaceMinScore: score1, SecondPlaceMinScore: score2, ThirdPlaceMinScore : score3 }, где score1 > score2 > score3 > 0 целые положительные числа
 */

/**
 * РЕЗУЛЬТАТ:
 *
 * Функция должна вернуть пользователей с занятыми ими местами
 * Массив вида (сортировка массива не важна): [{UserId: "id1", Place: user1Place}, ..., {UserId: "idN", Place: userNPlace}], где user1Place ... userNPlace это целые положительные числа равные занятым пользователями местами, id1 ... idN идентификаторы пользователей из массива users
 */

namespace Leaderboard.Services;

public class LeaderboardCalculator : ILeaderboardCalculator
{
    public IReadOnlyList<UserWithPlace> CalculatePlaces(IReadOnlyList<IUserWithScore> usersWithScores,
        LeaderboardMinScores leaderboardMinScores)
    {
        var minScores = new[]
        {
            leaderboardMinScores.FirstPlaceMinScore,
            leaderboardMinScores.SecondPlaceMinScore,
            leaderboardMinScores.ThirdPlaceMinScore
        };

        var sorted = usersWithScores.OrderByDescending(x => x.Score).ToList();
        var occupiedPlaces = new HashSet<int>();
        var result = new List<UserWithPlace>();

        for (var index = 0; index < sorted.Count; index++)
        {
            var user = sorted[index];
            var assignedPlace = TryGetPrizePlace(minScores, user.Score, occupiedPlaces);

            if (assignedPlace == null)
            {
               assignedPlace = FindFirstFreePlaceAfterPrizes(occupiedPlaces);
            }

            occupiedPlaces.Add(assignedPlace.Value);
            result.Add(new UserWithPlace(user.UserId, assignedPlace.Value));
        }
        
        return result;
    }

    private int? TryGetPrizePlace(int[] minScores, int score, HashSet<int> occupiedPlaces)
    {
        for (var place = 1; place <= 3; place++)
        {
            var minScore = minScores[place - 1];

            if (!occupiedPlaces.Contains(place) && score >= minScore) 
            {
                return place;
            }
        }

        return null;
    }

    private int FindFirstFreePlaceAfterPrizes(HashSet<int> occupiedPlaces) 
    { 
        var place = 4; 
        while (occupiedPlaces.Contains(place)) 
        {
            place++;
        }

        return place;
    }
}
