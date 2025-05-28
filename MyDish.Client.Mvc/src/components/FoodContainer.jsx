import './FoodContainer.css';
import { useNavigate } from "react-router-dom";
import { RiDeleteBinLine } from "react-icons/ri";

//function FoodContainer( {foodId, foodName, expiryDate, stockDate, image, category, quantity} ) {
    function FoodContainer( {foodId, foodName, image, expiryDate, stockDate, category, 
        quantity, measure, enough,
        foodcontainerClass, onFoodContainerClick} ) {

    const navigate = useNavigate();

     const expiryDateObj = new Date(expiryDate);

    const currentDate = new Date();

    const timeDiff = expiryDateObj - currentDate;
    const daysLeft = Math.ceil(timeDiff / (1000 * 3600 * 24));

   const stockDateString = new Date(stockDate).toLocaleDateString('nl-be')

    return (
        <div
            className={foodcontainerClass}  //"food-container"
            onClick={(e) => onFoodContainerClick(e)}  // Use foodId for the API call
            key={foodId}
        >
            {image != null ? (<img className="food-img" src={image} alt={foodName} />) : null}
            <h4>{foodName}</h4>
            <h6>
                {category != null ? (<span>Categorie: {category}</span>) : null  }</h6>
            { stockDate != null ? (<p style={{ color: daysLeft <= 0 ? 'red' : 'black' }}>{daysLeft <= 0 
                        ? "Is vervallen" : `Vervalt over ${daysLeft} dagen`}</p>)
                    : ""}
            <p>
                {quantity != null ? (<span>Hoeveelheid: {quantity}</span>) : null  } {measure != null ? (<span>{measure}</span>) : null }
            </p>

            {stockDate != null ? (<p>Ingebracht: {stockDateString}</p>) : "" }

            <div className={enough ? ('text-green-600') : ('text-red-400') }>{(enough) ? ("Voorradig"): 
                        (quantity != null ? ("Uit stock") : null)}</div> 
        
        </div>
    );

}

export default FoodContainer;
