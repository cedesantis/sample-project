using System;
using System.Collections.Generic;
using Common.Extensions;

namespace BusinessEntities
{
    public class Order : IdObject
    {
        private readonly List<Guid> _productIds = new List<Guid>();
        private DateTime _createdDate;

        private Guid _userId;

        public Guid UserId
        {
            get => _userId;
            private set => _userId = value;
        }

        public void SetUserId(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId was not provided.");
            _userId = userId;
        }

        public DateTime CreatedDate
        {
            get => _createdDate;
            private set => _createdDate = value;
        }

        public IEnumerable<Guid> ProductIds
        {
            get => _productIds;
            private set => _productIds.Initialize(value);
        }       

        public void SetCreatedDate(DateTime createdDate)
        {
            _createdDate = createdDate;
        }

        public void SetProductIds(IEnumerable<Guid> productIds)
        {
            _productIds.Initialize(productIds);
        }
    }
}