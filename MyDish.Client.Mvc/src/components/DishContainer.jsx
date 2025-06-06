import './FoodContainer.css';

function DishContainer({ dishId, dishName, image, children, onClick }) {

   return (
        <div
            className="food-container"
            key={dishId}
            onClick={onClick}
        >
            <img className="food-img" src={image}/>
            <h4>{dishName}</h4>
            <div className="food-buttons">
                {children}
            </div>
        </div>
    );
}

export default DishContainer;