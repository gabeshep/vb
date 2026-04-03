import { Routes, Route } from 'react-router-dom';
import MapPage from './pages/MapPage';
import RestaurantDetailPage from './pages/RestaurantDetailPage';

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<MapPage />} />
      <Route path="/restaurant/:id" element={<RestaurantDetailPage />} />
    </Routes>
  );
}
