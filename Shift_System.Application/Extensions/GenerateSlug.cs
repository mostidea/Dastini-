using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Common;

namespace Shift_System.Application.Extensions
{
  public class SlugGenerator
  {
    private readonly IUnitOfWork _unitOfWork;

    public SlugGenerator(IUnitOfWork unitOfWork)
    {
      _unitOfWork = unitOfWork;
    }

    public async Task<string> GenerateUniqueSlugAsync<TEntity>(Expression<Func<TEntity, string?>> slugSelector, int length = 5, string charSet = null) where TEntity : BaseAuditableEntity
    {
      charSet ??= string.Concat(Enumerable.Repeat("ABCDEGFH23456789", 2));
      var random = new Random();
      string slug;
      bool exists;
      do
      {
        slug = new string(Enumerable.Repeat(charSet, length).Select(s => s[random.Next(s.Length)]).ToArray());
        exists = await _unitOfWork.Repository<TEntity>().Entities.AnyAsync(e => EF.Property<string>(e, ((MemberExpression)slugSelector.Body).Member.Name) == slug);
      }
      while (exists);
      return slug;
    }
  }
}
