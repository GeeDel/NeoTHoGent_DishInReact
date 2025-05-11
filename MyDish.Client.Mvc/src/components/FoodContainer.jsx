import './FoodContainer.css';
import { useNavigate } from "react-router-dom";

function FoodContainer( {foodId, foodName, expiryDate, stockDate, image, category, quantity} ) {
    const navigate = useNavigate();

    const expiryDateObj = new Date(expiryDate);
    const currentDate = new Date();

    const timeDiff = expiryDateObj - currentDate;
    const daysLeft = Math.ceil(timeDiff / (1000 * 3600 * 24));

    return (
        <div
            className="food-container"
            onClick={() => navigate(`/food-detail/${foodId}`)}  // Use foodId for the API call
            key={foodId}
        >
            <img className="food-img" src={image} alt={foodName} />
            <h4>{foodName}</h4>
            <p style={{ color: daysLeft <= 0 ? 'red' : 'black' }}>Expires in {daysLeft} days</p>
            <p>Quantity: {quantity} g</p>
            <p>Category: {category}</p> 
            <p>Added on: {stockDate}</p>
        </div>
    );

    //maybe bij quantity : ipv g -> {unit}
}

export default FoodContainer;
