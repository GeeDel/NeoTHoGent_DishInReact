import './FoodContainer.css';
import { useNavigate } from "react-router-dom";

function DishContainer({ dishId, dishName, image }) {
// oorspronkelik function DishContainer({ dishId, dishName, expiryDate, image }) {
    const navigate = useNavigate();

  //  const expiryDateObj = new Date(expiryDate);
    const currentDate = new Date();

  //  const timeDiff = expiryDateObj - currentDate;
 //   const daysLeft = Math.ceil(timeDiff / (1000 * 3600 * 24));

    return (
        <div
            className="food-container"
            onClick={() => navigate(`/dish/${dishId}`)}  // Use foodId for the API call
            key={dishId}
        >
            <img className="food-img" src={image}/>
            <h4>{dishName}</h4>
        </div>
    );
}

export default DishContainer;
