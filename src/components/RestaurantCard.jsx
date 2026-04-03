export default function RestaurantCard({ restaurant, onClick, isSelected }) {
  return (
    <div
      className={`restaurant-card ${isSelected ? 'restaurant-card--selected' : ''}`}
      onClick={onClick}
    >
      <h3>{restaurant.name}</h3>
      <p className="card-cuisine">{restaurant.cuisine}</p>
      <p className="card-price">{restaurant.priceRange}</p>
      <p className="card-address">{restaurant.address}</p>
    </div>
  );
}
