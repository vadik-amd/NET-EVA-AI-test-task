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
        const int maxPrizePlace = 3;

        var minScores = new[]
        {
            leaderboardMinScores.FirstPlaceMinScore,
            leaderboardMinScores.SecondPlaceMinScore,
            leaderboardMinScores.ThirdPlaceMinScore
        };

        var sorted = usersWithScores.OrderByDescending(x => x.Score).ToList();

        var result = new List<UserWithPlace>();
        var nextPrizeWinningPlace = 0;
        var placeOffset = 0;
        for (var index = 0; index < sorted.Count; index++)
        {
            var user = sorted[index];
            var currentPosition = index + 1;
            if (currentPosition <= maxPrizePlace)
            {
                var prizePlace = TryGetPrizePlace(minScores, user, ref placeOffset, ref nextPrizeWinningPlace);
                result.Add(new UserWithPlace(user.UserId, prizePlace));
            }
            else
            {
                result.Add(new UserWithPlace(user.UserId, currentPosition + placeOffset));
            }
        }
        
        return result;
    }

    private int TryGetPrizePlace(int[] minScores, IUserWithScore user, ref int placeOffset, ref int nextPrizeWinningPlace)
    {
        for (var minScoreIndex = nextPrizeWinningPlace; minScoreIndex < minScores.Length; minScoreIndex++)
        {
            var minScore = minScores[minScoreIndex];

            if (IsUserCanGetMvpPlace(user, minScore))
            {
                nextPrizeWinningPlace++;
                return minScoreIndex + 1;
            }
            if(minScoreIndex == minScores.Length - 1)
            {
                placeOffset++;
                nextPrizeWinningPlace++; 
                return minScoreIndex + 1 + placeOffset;
            }
        }
        throw new InvalidOperationException("Unexpected LeaderboardMinScores");
    }

    private bool IsUserCanGetMvpPlace(IUserWithScore userWithScore, 
        int minScore)
    {
        return userWithScore.Score >= minScore;
    }
}
