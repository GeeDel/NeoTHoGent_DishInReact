import React from 'react'

const ButtonDelete = (props) => {
    const { onClick, children } = props;
    return (
    <button
      className="absolute -bottom-5 left-16 -mt-5 w-5 h-5
    rounded-full flex items-center justify-center text-red-500 border-red-500"
    onClick={onClick}>
    {children}
    </button>        )
}

export default ButtonDelete