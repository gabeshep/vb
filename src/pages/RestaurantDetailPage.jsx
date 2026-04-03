import { useParams, useNavigate } from 'react-router-dom';
import { Swiper, SwiperSlide } from 'swiper/react';
import { Pagination, Navigation } from 'swiper/modules';
import 'swiper/css';
import 'swiper/css/pagination';
import 'swiper/css/navigation';
import restaurants from '../data/restaurants';

export default function RestaurantDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const restaurant = restaurants.find((r) => r.id === parseInt(id));

  if (!restaurant) {
    return (
      <div className="not-found">
        <h2>Restaurant not found</h2>
        <button onClick={() => navigate('/')}>Back to Map</button>
      </div>
    );
  }

  return (
    <div className="detail-page">
      {/* Back button */}
      <button className="back-button" onClick={() => navigate('/')}>
        &larr; Back to Map
      </button>

      {/* Image Carousel */}
      <div className="image-carousel">
        <Swiper
          modules={[Pagination, Navigation]}
          pagination={{ clickable: true }}
          navigation
          loop
          spaceBetween={0}
          slidesPerView={1}
        >
          {restaurant.images.map((image, index) => (
            <SwiperSlide key={index}>
              <div className="slide">
                <img src={image.url} alt={image.caption} />
                <div className="slide-caption">{image.caption}</div>
              </div>
            </SwiperSlide>
          ))}
        </Swiper>
      </div>

      {/* Restaurant Info */}
      <div className="detail-content">
        <div className="detail-header">
          <h1>{restaurant.name}</h1>
          <span className="price-badge">{restaurant.priceRange}</span>
        </div>

        <div className="cuisine-tag">{restaurant.cuisine}</div>

        <p className="description">{restaurant.description}</p>

        <div className="divider" />

        {/* Info rows */}
        <div className="info-row">
          <span className="info-icon">&#128336;</span>
          <span>{restaurant.hours}</span>
        </div>

        <div className="info-row">
          <span className="info-icon">&#128205;</span>
          <span>{restaurant.address}</span>
        </div>

        {restaurant.phone && (
          <a href={`tel:${restaurant.phone}`} className="info-row info-link">
            <span className="info-icon">&#128222;</span>
            <span>{restaurant.phone}</span>
          </a>
        )}

        {/* Action Buttons */}
        <div className="action-buttons">
          {restaurant.menuUrl && (
            <a
              href={restaurant.menuUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="btn btn-primary"
            >
              View Menu
            </a>
          )}

          <a
            href={`https://maps.google.com/?daddr=${restaurant.lat},${restaurant.lng}`}
            target="_blank"
            rel="noopener noreferrer"
            className="btn btn-accent"
          >
            Directions
          </a>
        </div>

        {restaurant.website && (
          <a
            href={restaurant.website}
            target="_blank"
            rel="noopener noreferrer"
            className="btn btn-outline"
          >
            Visit Website
          </a>
        )}

        {/* Locally owned badge */}
        <div className="local-badge">
          <span>&#10003;</span> Locally Owned Maui Business
        </div>
      </div>
    </div>
  );
}
