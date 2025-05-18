import './App.css';
import Sidebar from './components/Sidebar';
import { HashRouter, Routes, Route } from 'react-router-dom';  // Only import Routes and Route here
import MainDashboard from './Pages/MainDashboard.jsx';
import FoodItemsPage from "./Pages/FoodItemsPage.jsx";
import DishesPage from "./Pages/DishesPage.jsx";
import ExpiredPage from "./Pages/ExpiredPage.jsx";
import FoodDetailsPage from "./Pages/FoodDetailsPage.jsx";
import ProductsPage from './Pages/ProductsPage.jsx';
import DishDetailsPage from "./Pages/DishDetailsPage.jsx";
import ManagingPage from "./Pages/ManagingPage.jsx";
//
/*import '@fontsource/roboto/300.css';
import '@fontsource/roboto/400.css';
import '@fontsource/roboto/500.css';
import '@fontsource/roboto/700.css';
*/


const App = () => {
    return (

        <div className="App">


                <HashRouter>
                    <Sidebar>  </Sidebar>
                    <div className="main-content"></div>
                    <Routes>
                            <Route path="/" element={<DishesPage />} />   // origeel MainDashboard
                            <Route path="/food-items" element={<FoodItemsPage />} />
                            <Route path="/dishes" element={<DishesPage />} /> 
                            <Route path="/dish/:dishId" element={<DishDetailsPage />} />  
                            <Route path="/expired" element={<ExpiredPage />} />
                            <Route path="/products" element={<ProductsPage />} />
                            <Route path="/managing" element={<ManagingPage/>} />
                         {/*   <Route path="/products/:productsId" element={<ProductsPage />} />   */}

                    </Routes>
                </HashRouter>         

        </div>
    );
};

export default App;



{/*
<HashRouter>

                           <Route path="/" element={<FoodItemsPage />} />   // origeel MainDashboard
                            <Route path="/food-items" element={<FoodItemsPage />} />
                            <Route path="/food-detail/:foodId" element={<FoodDetailsPage />} />   Update route param 
                            <Route path="/dishes" element={<DishesPage />} />  TODO: add Dishdetail page   origineel DishesPage
                            <Route path="/dish/:dishId" element={<DishDetailsPage />} />   TODO: add Dishdetail page 
                            <Route path="/expired" element={<ExpiredPage />} />
                            <Route path="/products" element={<ProductsPage />} />
                    commentarieer <Route path="/account" element={<AccountPage />} /> 
 </HashRouter>  
*/}
