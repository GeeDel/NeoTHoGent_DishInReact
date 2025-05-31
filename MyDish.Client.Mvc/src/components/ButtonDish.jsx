import React from 'react'

const ButtonDish = (props) => {
    const { onClick, children } = props;

    return (
    <button
      onClick={onClick}>
    {children}
    </button>     )
}

export default ButtonDish