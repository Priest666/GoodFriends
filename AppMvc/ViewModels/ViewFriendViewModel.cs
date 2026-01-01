using Models.Interfaces;

namespace AppMvc.ViewModels
{
    public class ViewFriendViewModel
    {
        public IFriend Friend { get; set; }
        public IAddress? Address { get; set; }
        public List<IPet> Pets { get; set; } = new List<IPet>();
        public List<IQuote> Quotes { get; set; } = new List<IQuote>();
    }
}
