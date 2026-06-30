function SearchBar({ value, onChange }) {
  return (
    <label className="search-box">
      <span>Search by name</span>
      <input
        onChange={(event) => onChange(event.target.value)}
        placeholder="Search medicines..."
        type="search"
        value={value}
      />
    </label>
  );
}

export default SearchBar;
