using System.Text.RegularExpressions;

namespace Moyba.AdventOfCode.Year2016
{
    using Room = (string name, long sector, string checksum);

    public class Day4(string[] _data) : IPuzzle
    {
        private static readonly Regex _RoomParser = new Regex(@"^([a-z\-]+)\-(\d+)\[([a-z]+)\]$", RegexOptions.Compiled);

        private readonly Room[] _rooms = _data.Transform<Room>(_RoomParser).ToArray();

        [PartOne("245102")]
        [PartTwo("324")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var realRooms = _rooms
                .Where(room => room.checksum.Equals(_Checksum(room.name)))
                .ToArray();

            var puzzle1 = realRooms
                .Sum(room => room.sector);

            yield return $"{puzzle1}";

            var puzzle2 = realRooms
                .Where(_IsNorthPoleStorage)
                .Single()
                .sector;

            yield return $"{puzzle2}";

            await Task.CompletedTask;
        }

        private static string _Checksum(string name)
        {
            var count = new int[26];
            foreach (var letter in name.Where(_ => _ != '-')) count[letter - 'a']++;

            return new string(count
                .Select((c, i) => (25 - i) + (c << 5))
                .OrderDescending()
                .Take(5)
                .Select(_ => (char)('z' - (_ & 0x1f)))
                .ToArray());
        }

        private static string _Decrypt(Room room)
            => new string(room.name.Select(_ => _Decrypt(_, room.sector)).ToArray());

        private static char _Decrypt(char c, long sector)
            => c switch
            {
                '-' => ' ',
                _ => (char)('a' + (((c - 'a') + sector) % 26))
            };

        private static bool _IsNorthPoleStorage(Room room)
            => "northpole object storage".Equals(_Decrypt(room));
    }
}
