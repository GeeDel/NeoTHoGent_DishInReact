import React from 'react'

const ButtonDelete = (props) => {
    const { onClick, children } = props;
    return (
    <button
      onClick={onClick}
    >
    {children}
    </button>        )
}

export default ButtonDelete