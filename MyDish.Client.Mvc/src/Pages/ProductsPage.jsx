import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import FunctionButton from '../components/FunctionButton.jsx';
//
import { useFormik } from "formik";
import * as Yup from "yup";

export default function ProductsPage() {
  const [error, setError] = useState(null); // State to handle potential errors
  const [loading, setLoading] = useState(true); // State to handle loading state
  const [showForm, setShowForm] = useState(false);
  const [producten, setProducten] = useState([]);
  const [foodItems, setFoodItems] = useState([]);

  //
  const addProduct = async (values) => {
      try{
              const itemId = parseInt(values.item);
              const productPayload = new FormData();
              productPayload.append("Hoeveelheid",values.quantity);
              productPayload.append("DatumInVoorraad", values.dateIn);
              productPayload.append("Houdbaarheidsdatum", values.dateTill);
              productPayload.append("VoedselItemId",itemId);
              productPayload.append("isVerwijderd", 0);
              const productResponse = await axiosInstance.postForm("/voedselvoorraad", productPayload,
                      { withCredentials: true }
                  );        
              // Reset form and close popup
              setProducten([...producten, productResponse.data]);
              setShowForm(false);

              formik.resetForm();
      } catch {
          console.log(error);
      }
      finally {
          setShowForm(false);
      }
  };
  //
const sortByName = () => {
      const sortedProducts = [...producten].sort((a, b) => 
          a.voedselNaam.localeCompare(b.voedselNaam)
      );
      setProducten(sortedProducts);
  };

const sortByCategory = () => {
    const sortedProducts = [...producten].sort((a, b) => 
        a.voedselgroepNaam.localeCompare(b.voedselgroepNaam)
    );
    setProducten(sortedProducts);
};


  //
  const validationSchema = Yup.object().shape({
      quantity: Yup.string().required("Hoeveelheid is verplicht!"),
      dateIn: Yup
        .date()
        .max(new Date(), "Een datum tot vandaag.")
        .required("Datum is verplicht!"),
      dateTill: Yup
        .date()
        .required("Datum is verplicht!")
        .min(Yup.ref("dateIn"), "Houdbaarbaarheidsdatum moet in de toekomst liggen."),
      item: Yup.string("").required("Item is verplicht!"),
      
  });
  //

  const formik = useFormik({
      initialValues: {
          quantity: "",
          dateIn: new Date(),
          dateTill: "",
          item: "0",
      },
      validationSchema: validationSchema,
      onSubmit: async (values) => addProduct(values),
  });


  useEffect(() => {
        getProducts();
  }, []);



  const getProducts = async () => {
        try {
            setLoading(true);  

            // Fetch dish details
            const productResponse = await axiosInstance.get(`/VoedselVoorraad`); 
            setProducten(productResponse.data);
            const itemResponse = await axiosInstance.get("/VoedselItems");
            setFoodItems(itemResponse.data);
        } catch (error) {
            console.error("Error fetching products :", error);
            setError("Kon geen productdefinities ophalen.");
        } finally {
            setLoading(false);  
        }
    };

  if (loading) {
    return <div>Loading...</div>;
  }

  return (
    <div className="dashboard">
      <div>
          <FunctionButton title="< Terug" isBackButton={true} />
      </div>
      <Heading subheading="Producten in voorraad" />
      <div>
          {(error) 
          ? <p style={{color: 'red'}}>{error}</p> 
          : <p className="hidden"></p>}
      </div>

      <div className="buttons-row">
        <FunctionButton title={"Sorteer op naam"} onClick={sortByName} />
        <FunctionButton title={"Sorteer op categorie"} onClick={sortByCategory} />
      </div>
      <div className="food-containers">
        {producten.length > 0 ? (
          producten.map((product) => (
            <FoodContainer
              key={`product_${product.id}`}
              foodName={product.voedselNaam}
              foodId={product.Id}
              expiryDate={product.houdbaarheidsdatum}
              stockDate = {product.datumInVoorraad}
              quantity={product.hoeveelheid}
              measure={product.voedselEenheid}
              category= {product.voedselgroepNaam}
              image={product.fotoBestandsnaam}
              enough={product.hoeveelheid > 0}
              foodcontainerClass="food-container"
              onFoodContainerClick={null}

            />
          ))
        ) : (
          <p>Geen producten bescikbaar.</p>
        )}
      </div>
      <div className="buttons-row">
        { !showForm && <button className="add-button" onClick={() => setShowForm(true)}>Voeg product toe</button> }
    </div> 
    {showForm && (
    <form method="POST"  className="popup"  onSubmit={formik.handleSubmit}>
      <div className="popup-content">
      <h2>Voeg een product toe</h2>
      <label>Categorie:
        <select name="item" value={formik.values.item} onChange={formik.handleChange}>
                <option key="groupOption_0" value="0">Maak je keuze</option>
                {foodItems.map((s)  => (
                    <option key={s.id} value= {s.id}>
                        {s.voedselItemNaam} - {s.eenheid}
                    </option>

                ))}
        </select>

        <div>{(formik.touched.item && formik.errors.item) 
            ? <p style={{color: 'red'}}>{formik.errors.category}</p> 
            : <p className="hidden"></p>}
        </div>
        </label>
      

        <label>Hoeveelheid:</label>
        <input type="text" name="quantity" value={formik.values.quantity} 
              onChange={formik.handleChange} />
        <div>{(formik.touched.quantity && formik.errors.quantity) 
                        ? <p style={{color: 'red'}}>{formik.errors.quantity}</p> 
                        : <p className="hidden"></p>}
        </div>
        <label>Datum in:</label>
        <input type="date" name="dateIn" value={formik.values.dateIn} placeholder="dd-mm-yyyy"
            onChange={formik.handleChange} onBlur={formik.handleBlur}/>
        <div>{(formik.touched.dateIn && formik.errors.dateIn) 
                        ? <p style={{color: 'red'}}>{formik.errors.dateIn}</p> 
                        : <p className="hidden"></p>}
        </div>
        <label>Houdbaarheidsdatum:</label>
        <input type="date" name="dateTill" value={formik.values.dateTill} placeholder="dd-mm-yyyy"
            onChange={formik.handleChange} onBlur={formik.handleBlur}/>
        <div>{(formik.touched.dateTill && formik.errors.dateTill) 
                        ? <p style={{color: 'red'}}>{formik.errors.dateTill}</p> 
                        : <p className="hidden"></p>}
        </div>

        <div className="popup-buttons">
            <button onClick={() => {
                formik.resetForm();
                setShowForm(false);}}>Annuleer</button>
            <button type="submit">Voeg toe</button>
        </div>
        </div>
    </form>
)}  
      <div>
            <FunctionButton title="< Terug" isBackButton={true} />
        </div>
    </div>
  );
}
