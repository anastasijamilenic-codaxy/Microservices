using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using System.ComponentModel.DataAnnotations;
using Users.Models;
using Users.Repositories;

namespace Users.Workers
{
    public class CreateUserRequest : IRequest<CreateUserResponse>
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z''-'\s]{1,40}")]

        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; } 

        public UserStatus Status { get; set; } = UserStatus.Active;
    }

    public class CreateUserResponse
    {
        public User User { get; set; } = null!;
    }

    [OriginalName("USERS_create")]

    public class CreateUserHandler : TaskRequestHandler<CreateUserRequest, CreateUserResponse>
    {
        private readonly IUserRepository _repository;

        public CreateUserHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public override Task<CreateUserResponse> Handle(CreateUserRequest request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Username = request.Username,
                PasswordHash = request.PasswordHash,
                Status = request.Status
            };

            var created = _repository.Create(user);

            return Task.FromResult(new CreateUserResponse
            {
                User = created
            });
        }
    }
}
