using Domain.GiftPacks;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Wishes
{
    public class Wish
    {
        private readonly List<WishGiftPack> _wishGiftPacks = [];
        private readonly List<WishLetter> _letters = [];

        public WishId Id { get; }
        public string Receiver { get; private set; }
        public string Description { get; private set; }
        public int GoodnessScore { get; private set; }
        public WishAttributes Attributes { get; private set; }
        public DateTime CreatedAt { get; }
        public DateTime? UpdatedAt { get; private set; }

        public IReadOnlyCollection<WishGiftPack> WishGiftPacks => _wishGiftPacks;
        public IReadOnlyCollection<WishLetter> Letters => _letters;

        private Wish()
        {
            Id = null!;
            Receiver = null!;
            Description = null!;
            Attributes = null!;
        }

        private Wish(WishId id, string receiver, string description, int goodnessScore, WishAttributes attributes)
        {
            Id = id;
            Receiver = receiver;
            Description = description;
            GoodnessScore = goodnessScore;
            Attributes = attributes;
            CreatedAt = DateTime.UtcNow;
        }

        public static Wish New(
            WishId id,
            string receiver,
            string description,
            int goodnessScore,
            WishAttributes attributes,
            IEnumerable<GiftPackId> giftPackIds)
        {
            var wish = new Wish(id, receiver, description, goodnessScore, attributes);

            foreach (var giftPackId in giftPackIds.ToHashSet())
            {
                wish._wishGiftPacks.Add(WishGiftPack.New(id, giftPackId));
            }

            return wish;
        }

        public void UpdateDetails(string receiver, string description, int goodnessScore, WishAttributes attributes)
        {
            Receiver = receiver;
            Description = description;
            GoodnessScore = goodnessScore;
            Attributes = attributes;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SyncGiftPacks(IEnumerable<GiftPackId> giftPackIds)
        {
            var target = giftPackIds.ToHashSet();

            _wishGiftPacks.RemoveAll(link => !target.Contains(link.GiftPackId));

            var existing = _wishGiftPacks.Select(link => link.GiftPackId).ToHashSet();

            foreach (var giftPackId in target.Where(id => !existing.Contains(id)))
            {
                _wishGiftPacks.Add(WishGiftPack.New(Id, giftPackId));
            }

            UpdatedAt = DateTime.UtcNow;
        }

        public WishLetter AddLetter(WishLetterId letterId, string originalName)
        {
            var letter = WishLetter.New(letterId, Id, originalName);
            _letters.Add(letter);
            UpdatedAt = DateTime.UtcNow;
            return letter;
        }

        public void RemoveLetter(WishLetterId letterId)
        {
            if (_letters.RemoveAll(letter => letter.Id == letterId) > 0)
            {
                UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
