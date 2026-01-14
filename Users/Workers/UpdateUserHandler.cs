using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using System.ComponentModel.DataAnnotations;
using Users.Models;
using Users.Repositories;

namespace Users.Workers
{
    public class UpdateUserRequest : IRequest<UpdateUserResponse>
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z''-'\s]{1,40}")]

        public string Username { get; set; } 

        public string? PasswordHash { get; set; }
        public UserStatus? Status { get; set; }
    }

    public class UpdateUserResponse
    {
        public User User { get; set; }

    }

    [OriginalName("USERS_update")]

    public class UpdateUserHandler : TaskRequestHandler<UpdateUserRequest, UpdateUserResponse>
    {
        private readonly IUserRepository _repository;

        public UpdateUserHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public override Task<UpdateUserResponse> Handle(UpdateUserRequest request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Username = request.Username,
                PasswordHash = request.PasswordHash ?? string.Empty,
                Status = request.Status ?? UserStatus.Unknown
            };

            var updated = _repository.Update(user);

            return Task.FromResult(new UpdateUserResponse
            {
                User = updated
            });
        }
    }
}
