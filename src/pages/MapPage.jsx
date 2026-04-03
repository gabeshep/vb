import { useState, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { GoogleMap, useJsApiLoader, MarkerF, InfoWindowF } from '@react-google-maps/api';
import restaurants from '../data/restaurants';
import RestaurantCard from '../components/RestaurantCard';

const MAUI_CENTER = { lat: 20.8783, lng: -156.45 };

const mapContainerStyle = {
  width: '100%',
  height: '100%',
};

const mapOptions = {
  disableDefaultUI: false,
  zoomControl: true,
  mapTypeControl: false,
  streetViewControl: false,
  fullscreenControl: false,
  styles: [
    {
      featureType: 'poi.business',
      stylers: [{ visibility: 'off' }],
    },
  ],
};

export default function MapPage() {
  const navigate = useNavigate();
  const [selectedRestaurant, setSelectedRestaurant] = useState(null);
  const [map, setMap] = useState(null);

  const { isLoaded, loadError } = useJsApiLoader({
    googleMapsApiKey: import.meta.env.VITE_GOOGLE_MAPS_API_KEY || '',
  });

  const onLoad = useCallback((mapInstance) => {
    setMap(mapInstance);
  }, []);

  const handleMarkerClick = (restaurant) => {
    setSelectedRestaurant(restaurant);
    if (map) {
      map.panTo({ lat: restaurant.lat, lng: restaurant.lng });
    }
  };

  const handleCardClick = (restaurant) => {
    navigate(`/restaurant/${restaurant.id}`);
  };

  const handleInfoWindowClick = (restaurant) => {
    navigate(`/restaurant/${restaurant.id}`);
  };

  if (loadError) {
    return (
      <div className="map-fallback">
        <div className="map-fallback-content">
          <h2>Maui Eats</h2>
          <p>Map could not load. Browse restaurants below:</p>
          <div className="fallback-list">
            {restaurants.map((r) => (
              <div key={r.id} className="fallback-item" onClick={() => navigate(`/restaurant/${r.id}`)}>
                <h3>{r.name}</h3>
                <p>{r.cuisine} &middot; {r.priceRange}</p>
                <p className="fallback-address">{r.address}</p>
              </div>
            ))}
          </div>
        </div>
      </div>
    );
  }

  if (!isLoaded) {
    return (
      <div className="loading">
        <div className="loading-spinner" />
        <p>Loading map...</p>
      </div>
    );
  }

  return (
    <div className="map-page">
      {/* Header */}
      <div className="map-header">
        <h1>Maui Eats</h1>
        <p>Locally Owned Restaurants</p>
      </div>

      {/* Map */}
      <div className="map-container">
        <GoogleMap
          mapContainerStyle={mapContainerStyle}
          center={MAUI_CENTER}
          zoom={10}
          options={mapOptions}
          onLoad={onLoad}
        >
          {restaurants.map((restaurant) => (
            <MarkerF
              key={restaurant.id}
              position={{ lat: restaurant.lat, lng: restaurant.lng }}
              title={restaurant.name}
              onClick={() => handleMarkerClick(restaurant)}
            />
          ))}

          {selectedRestaurant && (
            <InfoWindowF
              position={{ lat: selectedRestaurant.lat, lng: selectedRestaurant.lng }}
              onCloseClick={() => setSelectedRestaurant(null)}
            >
              <div className="info-window" onClick={() => handleInfoWindowClick(selectedRestaurant)}>
                <h3>{selectedRestaurant.name}</h3>
                <p>{selectedRestaurant.cuisine} &middot; {selectedRestaurant.priceRange}</p>
                <span className="info-window-cta">Tap to view &rarr;</span>
              </div>
            </InfoWindowF>
          )}
        </GoogleMap>
      </div>

      {/* Bottom restaurant list */}
      <div className="restaurant-list">
        <div className="restaurant-list-inner">
          {restaurants.map((restaurant) => (
            <RestaurantCard
              key={restaurant.id}
              restaurant={restaurant}
              onClick={() => handleCardClick(restaurant)}
              isSelected={selectedRestaurant?.id === restaurant.id}
            />
          ))}
        </div>
      </div>
    </div>
  );
}
