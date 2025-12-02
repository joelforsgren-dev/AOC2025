// See https://aka.ms/new-console-template for more information
using System.Text;

Console.WriteLine("Hello, World!");
var input = "199617-254904,7682367-7856444,17408-29412,963327-1033194,938910234-938964425,3207382-3304990,41-84,61624-105999,1767652-1918117,492-749,85-138,140-312,2134671254-2134761843,2-23,3173-5046,16114461-16235585,3333262094-3333392446,779370-814446,26-40,322284296-322362264,6841-12127,290497-323377,33360-53373,823429-900127,17753097-17904108,841813413-841862326,518858-577234,654979-674741,773-1229,2981707238-2981748769,383534-468118,587535-654644,1531-2363";
var inputs = "95-115";

List<string> ranges = inputs.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(r => r.Trim()).ToList();

static bool IsInvalidId(long n)
{
    var s = n.ToString();
    int len = s.Length;
    // Need at least two repeats -> period <= len/2
    for (int p = 1; p <= len / 2; p++)
    {
        if (len % p != 0) continue;
        var pattern = s.Substring(0, p);
        // Build repeated string efficiently
        var sb = new StringBuilder(len);
        int repeats = len / p;
        for (int k = 0; k < repeats; k++) sb.Append(pattern);
        if (sb.ToString() == s) return true;
    }
    return false;
}

long sum = 0;
long count = 0;

foreach (var range in ranges)
{
    var bounds = range.Split('-', StringSplitOptions.RemoveEmptyEntries);
    if (bounds.Length != 2) continue;
    if (!long.TryParse(bounds[0], out var lower)) continue;
    if (!long.TryParse(bounds[1], out var upper)) continue;
    if (lower > upper) (lower, upper) = (upper, lower);
    for (long i = lower; i <= upper; i++)
    {
        if (IsInvalidId(i))
        {
            sum += i;
            count++;
        }
    }
}

Console.ReadLine();