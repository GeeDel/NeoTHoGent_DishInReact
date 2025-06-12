import axios from "axios";
import { useState } from "react";
import { useFormik } from 'formik';
import React from 'react'
import { useNavigate } from 'react-router-dom';
import * as Yup from 'yup';

const registerValidationScherma = Yup.object().shape({
  name: Yup.string().min(2).required(),
  email: Yup.string().email().required(),
  password: Yup.string().min(8, "Minstens 8 karakters.")
      .matches(/(?=.*[a-z])(?=.*[A-Z])\w+/, "Jouw paswoord moet minstens een hoofletter en kleine letter hebben.").required(),
  confirmpassword: Yup.string().required
       .oneOf([Yup.ref('password')], 'Paswoorden moeten gelijk zijn')
    })

const RegisterPage = () => {

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");

   const handleRegister = async (e, values) => {
    e.preventDefault();
    try {

      await axios.post("https://localhost:5001/api/register", {
        email: values.email,
        password: values.password,
      });
      setMessage("Registratie gelukt. Je kunt nu inloggen.");
    } catch (error) {
      setMessage("Fout: " + (error.response?.data[0]?.description || error.message));
    }
  };

  const formik = useFormik({
    initialValues:{
      email: "",
      password: "",
    },
    validationSchema: registerValidationScherma,
    onSubmit: async (values) => handleRegister(values)
  });

  return (
    <div className="popup-content">
      <h1>Registreren</h1>

      <form method="post" onSubmit={formik.handleSubmit}> 
        <input
        name='email'
        id='email'
        type='email' 
        placeholder='Emailadres' 
        value={formik.values.email} 
        onChange={formik.handleChange}
        />
        <div>{(formik.touched.email && formik.errors.email) 
              ? <p style={{color: 'red'}}>{formik.errors.email}</p> 
              : <p className="hidden"></p>}
        </div>

        <input
        name='password' 
        id='password' 
        type='password' 
        placeholder='Wachtwoord' 
        value={formik.values.password} 
        onChange={formik.handleChange}
        />
      <div>{(formik.touched.password && formik.errors.password) 
          ? <p style={{color: 'red'}}>{formik.errors.password}</p> 
          : <p className="hidden"></p>}
        </div>
        <input 
        name='confirmpassword' 
        id='confirmpassword' 
        type='password' 
        placeholder='Herhaal wachtwoord' 
        value={formik.values.confirmpassword} 
        onChange={formik.handleChange}
        />
      <div>{(formik.touched.password && formik.errors.confirmpassword) 
          ? <p style={{color: 'red'}}>{formik.errors.confirmpassword}</p> 
          : <p className="hidden"></p>}
        </div>
        
      <button
      type='submit'>Registreer</button>
    </form>
    {message && <p>{message}</p>}      
       
    </div>
  )
}

export default RegisterPage