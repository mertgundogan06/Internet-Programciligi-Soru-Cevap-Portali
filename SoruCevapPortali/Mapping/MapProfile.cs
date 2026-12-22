using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>()
                .ForMember(d => d.QuestionCount, o => o.MapFrom(s => s.Questions != null ? s.Questions.Count : 0));
            CreateMap<CategoryModel, Category>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Questions, o => o.Ignore())
                .ForMember(d => d.Created, o => o.Ignore())
                .ForMember(d => d.Updated, o => o.Ignore());

            CreateMap<Question, QuestionModel>()
                .ForMember(d => d.Tags, o => o.MapFrom(s => string.Join(", ", s.Tags.Select(t => t.Name))))
                .ForMember(d => d.Categories, o => o.Ignore());
            CreateMap<QuestionModel, Question>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title.Trim()))
                .ForMember(d => d.Content, o => o.MapFrom(s => s.Content.Trim()))
                .ForMember(d => d.Tags, o => o.Ignore())
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.ViewCount, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.Answers, o => o.Ignore())
                .ForMember(d => d.Votes, o => o.Ignore())
                .ForMember(d => d.Created, o => o.Ignore())
                .ForMember(d => d.Updated, o => o.Ignore());

            CreateMap<AnswerModel, Answer>()
                .ForMember(d => d.Content, o => o.MapFrom(s => s.Content.Trim()))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Question, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.IsAccepted, o => o.Ignore())
                .ForMember(d => d.Votes, o => o.Ignore());

            CreateMap<RegisterModel, AppUser>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.UserName.Trim()))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()))
                .ForMember(d => d.PasswordHash, o => o.Ignore());

            CreateMap<AppUser, ProfileEditModel>();
            CreateMap<ProfileEditModel, AppUser>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()));

            CreateMap<AppUser, UserModel>()
                .ForMember(d => d.IsLocked, o => o.MapFrom(s => s.LockoutEnd.HasValue && s.LockoutEnd.Value > DateTimeOffset.Now))
                .ForMember(d => d.Roles, o => o.Ignore());

            CreateMap<IdentityRole, RoleModel>()
                .ForMember(d => d.UserCount, o => o.Ignore());
            CreateMap<RoleModel, IdentityRole>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()));
        }
    }
}
