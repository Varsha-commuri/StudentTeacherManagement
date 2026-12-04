using System.Security.Cryptography;
namespace StudentTeacher.Api.Security;
public sealed class Pbkdf2PasswordHasher : IPasswordHasher {
 private const int Iterations=210000; private const int SaltSize=16; private const int KeySize=32;
 public string Hash(string password) { var salt=RandomNumberGenerator.GetBytes(SaltSize); var key=Rfc2898DeriveBytes.Pbkdf2(password,salt,Iterations,HashAlgorithmName.SHA256,KeySize); return $"PBKDF2-SHA256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}"; }
 public bool Verify(string password,string storedHash) { try { var p=storedHash.Split('$'); if(p.Length!=4 || p[0]!="PBKDF2-SHA256") return false; var iterations=int.Parse(p[1]); if(iterations<100000 || iterations>1000000) return false; var salt=Convert.FromBase64String(p[2]); var expected=Convert.FromBase64String(p[3]); var actual=Rfc2898DeriveBytes.Pbkdf2(password,salt,iterations,HashAlgorithmName.SHA256,expected.Length); return CryptographicOperations.FixedTimeEquals(actual,expected); } catch { return false; } }
}
