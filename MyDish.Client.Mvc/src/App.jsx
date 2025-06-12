import './App.css';
import Sidebar from './components/Sidebar';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import RequireAuth from "./auth/RequireAuth.jsx";
import Callback from "./routes/Callback.jsx";
//
import MainDashboard from './Pages/MainDashboard.jsx';
import FoodItemsPage from "./Pages/FoodItemsPage.jsx";
import DishesPage from "./Pages/DishesPage.jsx";
import ExpiredPage from "./Pages/ExpiredPage.jsx";
import FoodDetailsPage from "./Pages/FoodDetailsPage.jsx";
import ProductsPage from './Pages/ProductsPage.jsx';
import DishDetailsPage from "./Pages/DishDetailsPage.jsx";
import ManagingPage from "./Pages/ManagingPage.jsx";
import CallbackPage from './Pages/CallBackPage.jsx';

//
//import RegisterPage from "./pages/RegisterPage";
//
const App = () => {
    
    return (

        <div className="App">

                <BrowserRouter>
                    <Sidebar />  
                    <div className="main-content">
                    <Routes>
                            <Route path="/callback" element={<CallbackPage />} />
                            <Route path="/" element={<RequireAuth><MainDashboard /></RequireAuth>} />
                            <Route path="/food-items" element={<RequireAuth><FoodItemsPage /></RequireAuth>} />
                            <Route path="/dishes" element={<RequireAuth><DishesPage /></RequireAuth>} />
                            <Route path="/dish/:dishId" element={<RequireAuth><DishDetailsPage /></RequireAuth>} />  
                            <Route path="/expired" element={<RequireAuth><ExpiredPage /></RequireAuth>} />
                            <Route path="/products" element={<RequireAuth><ProductsPage /></RequireAuth>} />
                            <Route path="/managing" element={<RequireAuth><ManagingPage/></RequireAuth>} />
{/* zelf registreren niet toelaten            <Route path="/register" element={<RegisterPage />} />   */}
                    </Routes>
                    </div>
                </BrowserRouter>

        </div>
    );
};

export default App;

