import './FoodContainer.css';
import { useNavigate } from "react-router-dom";

//function FoodContainer( {foodId, foodName, expiryDate, stockDate, image, category, quantity} ) {
    function FoodContainer( {foodId, foodName, image, expiryDate, stockDate, category, quantity, measure, enough} ) {

    const navigate = useNavigate();

     const expiryDateObj = new Date(expiryDate);

    const currentDate = new Date();

    const timeDiff = expiryDateObj - currentDate;
    const daysLeft = Math.ceil(timeDiff / (1000 * 3600 * 24));

   const stockDateString = new Date(stockDate).toLocaleDateString('nl-be')
 //   const enough = quantity <= instock;

    return (
        <div
            className="food-container"
            onClick={() => navigate(`/food-detail/${foodId}`)}  // Use foodId for the API call
            key={foodId}
        >
            {image != null ? (<img className="food-img" src={image} alt={foodName} />) : null}
            <h4>{foodName}</h4>
            { stockDate != null ? (<p style={{ color: daysLeft <= 0 ? 'red' : 'black' }}>{daysLeft <= 0 
                        ? "Is vervallen" : `Vervalt over ${daysLeft} dagen`}</p>)
                    : ""}
            {quantity != null ? (<p>Hoeveelheid: {quantity}   {measure != null ? (<p>{measure}</p>) : null }</p> ): null}

            {category != null ? (<p>Categorie: {category}</p> ) : null }

            {stockDate != null ? (<p>Ingebracht: {stockDateString}</p>) : "" }

            <div className={enough ? ('text-green-600') : ('text-red-400') }>{(enough) ? ("Voorradig"): ("Uit stock")}</div> 
        
        </div>
    );

}

export default FoodContainer;
