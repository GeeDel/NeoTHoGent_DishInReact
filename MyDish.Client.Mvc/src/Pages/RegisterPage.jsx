import { useFormik } from 'formik';
import React from 'react'
import { useNavigate } from 'react-router-dom';
import * as Yup from 'yup';

const registerValidationScherma = Yup.object().shape({
  name: Yup.string().min(2).required(),
  email: Yup.string().email().required(),
  password: Yup.string().min(8, "Pasword must be 8 or more characters")
      .matches(/(?=.*[a-z])(?=.*[A-Z])\w+/, "Password ahould contain at least one uppercase and lowercase character").required(),
})

const RegisterPage = () => {
  const navigate = useNavigate();

  const formik = useFormik({
    initialValues:{
      name: "",
      email: "",
      password: "",
    },
    onSubmit: (values)=>{
      console.log(values);
    },
  })
  return (
    <div className=''>
      <h1>Registreren</h1>

      <form onSubmit={formik.handleSubmit}> 
      <div>
        <input 
        id='Name' 
        type='text' 
        placeholder='Volledige naam'
        value={formik.values.name} 
        onChange={formik.handleChange}
         />
      </div>

      <div>
        <input
        id='email'
        type='text' 
        placeholder='Email' 
        value={formik.values.email} 
        onChange={formik.handleChange}
        />
      </div>


      <div>
        <input 
        id='password' 
        type='password' 
        placeholder='Wachtwoord' 
        value={formik.values.password} 
        onChange={formik.handleChange}
        />
      </div>
        

        
        <div>
          <button onClick={()=>{
        navigate("/Login");
      }} >AL EEN ACCOUNT?</button>
        </div>
        

      <button
      type='submit'
      >REGISTREREN</button>
      </form>
      
       
    </div>
  )
}

export default RegisterPage