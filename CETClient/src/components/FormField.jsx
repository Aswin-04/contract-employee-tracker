const FormField = ({
  label,
  type,
  name,
  value,
  error,
  onChange,
  placeholder = "",
  required,
}) => {
  return (
    <div>
      <label htmlFor={name} className=" form-label fw-medium">
        {label}
      </label>
      <input
        id={name}
        type={type}
        name={name}
        value={value}
        placeholder={placeholder || `Enter your ${name}`}
        onChange={onChange}
        className={`form-control ${error ? "is-invalid" : ""}`}
        required={required}
      ></input>
      {error && <div className="invalid-feedback">{error}</div>}
    </div>
  );
};

export default FormField;
