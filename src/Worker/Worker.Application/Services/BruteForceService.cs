using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Worker.Application.DTOs;

namespace Worker.Application.Services;

public class BruteForceService : IBruteForceService
{
    private readonly ILogger<BruteForceService> _logger;

    public BruteForceService(ILogger<BruteForceService> logger)
    {
        _logger = logger;
    }

    public async Task<List<string>> FindMatchesAsync(CrackTaskDto task)
    {
        var found = new List<string>();
        var targetHash = task.Hash.ToLowerInvariant();
        var alphabet = task.Alphabet.ToCharArray();

        await Task.Run(() =>
        {
            // Generate all possible strings up to maxLength
            for (int length = 1; length <= task.MaxLength; length++)
            {
                GenerateStrings(alphabet, length, task.PartNumber, task.PartCount, targetHash, found);
            }
        });

        return found;
    }

    private void GenerateStrings(
        char[] alphabet,
        int length,
        int partNumber,
        int partCount,
        string targetHash,
        List<string> found)
    {
        var alphabetSize = alphabet.Length;
        var totalCombinations = (long)Math.Pow(alphabetSize, length);
        
        // Start from the first index that belongs to this part
        long startIndex = partNumber;
        
        for (long index = startIndex; index < totalCombinations; index += partCount)
        {
            // Convert index to base-alphabet representation
            var indices = IndexToIndices(index, length, alphabetSize);
            var candidate = BuildString(alphabet, indices);
            var hash = ComputeMD5(candidate);

            if (hash == targetHash)
            {
                found.Add(candidate);
                _logger.LogInformation("Found match: {Candidate} -> {Hash}", candidate, hash);
            }
        }
    }

    private int[] IndexToIndices(long index, int length, int alphabetSize)
    {
        var indices = new int[length];
        long remaining = index;
        
        for (int i = length - 1; i >= 0; i--)
        {
            indices[i] = (int)(remaining % alphabetSize);
            remaining /= alphabetSize;
        }
        
        return indices;
    }

    private string BuildString(char[] alphabet, int[] indices)
    {
        var sb = new StringBuilder(indices.Length);
        foreach (var index in indices)
        {
            sb.Append(alphabet[index]);
        }
        return sb.ToString();
    }


    private string ComputeMD5(string input)
    {
        using var md5 = MD5.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        var hashBytes = md5.ComputeHash(bytes);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }
}
