using Entity.Modals;
using Repositories.Contracts;
using Services.Concrats;

namespace Services
{
    public class MemberManager : IMemberService
    {
        private readonly IRepositoryManager _manager;

        public MemberManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        /// <summary>
        ///  Get All Members
        /// </summary>
        /// <param name="trackChanges"></param>
        /// <returns></returns>
        public IEnumerable<Member> GetAllMembers(bool trackChanges)
        {
            return _manager.Member.GetAllMembers(trackChanges);
        }

        /// <summary>
        ///  Create One Member
        /// </summary>
        /// <param name="member"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public Member CreateOneMember(Member member)
        {
            if (member == null)
                throw new ArgumentNullException(nameof(member));
            _manager.Member.CreateOneMember(member);
            _manager.Save();
            return member;
        }

        /// <summary>
        /// Get One Member By Id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="trackChanges"></param>
        /// <returns></returns>
        public Member GetOneMemberById(int id, bool trackChanges)
        {
            return _manager.Member.GetOneMemberById(id, trackChanges);
        }

        /// <summary>
        /// Update One Member
        /// </summary>
        /// <param name="id"></param>
        /// <param name="member"></param>
        /// <param name="trackChanges"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public void UpdateOneMember(int id, Member member, bool trackChanges)
        {
            var entity = _manager.Member.GetOneMemberById(id, true);
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            if (member == null)
                throw new ArgumentNullException(nameof(member));
            if (entity.Id != member.Id)
                throw new ArgumentException("Member ID mismatch");
            entity.FirstName = member.FirstName;
            entity.LastName = member.LastName;
            entity.Email = member.Email;
            entity.PhoneNumber = member.PhoneNumber;
            _manager.Member.UpdateOneMember(entity);
            _manager.Save();

        }
        /// <summary>
        /// Delete One Member
        /// </summary>
        /// <param name="id"></param>
        /// <param name="trackChanges"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void DeleteOneMember(int id, bool trackChanges)
        {
            var entity = _manager.Member.GetOneMemberById(id, trackChanges);
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            _manager.Member.DeleteOneMember(entity);
            _manager.Save();
        }

    }
}
