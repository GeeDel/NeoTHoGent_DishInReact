// Array of food items, can be dynamic later (e.g., from an API)
import chickenImage from "../assets/chicken.png";
import salmonImage from "../assets/salmon.png";
import aspergesImage from "../assets/asperges.png";
import tomatoImage from "../assets/tomato.png";
import bananaImage from "../assets/banana.png";
import applesImage from "../assets/apples.png";
import beefImage from "../assets/beef.png";

const foodItems = [
    { foodName: "Chicken", expiryDate: "2 days", image: chickenImage },
    { foodName: "Salmon", expiryDate: "1 day", image: salmonImage },
    { foodName: "Asperges", expiryDate: "3 days", image: aspergesImage },
    { foodName: "Tomatoes", expiryDate: "2 days", image: tomatoImage },
    { foodName: "Banana", expiryDate: "1 day", image: bananaImage },
    { foodName: "Apples", expiryDate: "3 days", image: applesImage },
    { foodName: "Beef", expiryDate: "2 days", image: beefImage },
];
export default foodItems;
