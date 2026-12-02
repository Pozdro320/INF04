import { useState } from 'react';
import './App.css';

function App() {
  const [adres, setAdres] = useState('');
  const [login, setLogin] = useState('');
  const [haslo, setHaslo] = useState('');

  const [czyGenerowane, setCzyGenerowane] = useState(true);
  const [podsumowanie, setPodsumowanie] = useState(null);

  const obsluzZapis = (e) => {
    e.preventDefault();

    setPodsumowanie({
      adres: adres,
      login: login,
      haslo: haslo,
      czyGenerowane: czyGenerowane
    });
  };

  return (
    <section className="container mt-4">
      <div>
        <h1>Menedżer haseł - wykonał 00000000000</h1>

        <form onSubmit={obsluzZapis}>
          <div className="mb-3">
            <label htmlFor="adres" className="form-label">Adres WWW:</label>
            <input
              type="text"
              className="form-control"
              id="adres"
              placeholder="Adres strony WWW"
              value={adres}
              onChange={(e) => setAdres(e.target.value)}
            />
          </div>

          <div className="mb-3">
            <label htmlFor="login" className="form-label">Login:</label>
            <input
              type="text"
              className="form-control"
              id="login"
              placeholder="Twój login"
              value={login}
              onChange={(e) => setLogin(e.target.value)}
            />
          </div>

          <div className="form-check mb-3">
            <input
              type="checkbox"
              className="form-check-input"
              id="wygeneruj"
              checked={czyGenerowane}
              onChange={(e) => setCzyGenerowane(e.target.checked)}
            />
            <label htmlFor="wygeneruj" className="form-check-label">
              Generuj hasło automatycznie
            </label>
          </div>

          <div className="mb-3">
            <label htmlFor="haslo" className="form-label">Hasło:</label>
            <input
              type="password"
              className="form-control"
              id="haslo"
              value={haslo}
              onChange={(e) => setHaslo(e.target.value)}
              disabled={czyGenerowane}
            />
          </div>

          <button type="submit" className="btn btn-primary">
            Zapisz
          </button>
        </form>
      </div>

      {podsumowanie && (
        <div className="mt-4">
          <p className="p-2 text-primary lead">
            Adres: {podsumowanie.adres}
          </p>

          <p className="p-2">
            Login: {podsumowanie.login}
          </p>

          <p className="p-2">
            {podsumowanie.czyGenerowane
              ? 'Hasło automatycznie generowane'
              : `Hasło: ${podsumowanie.haslo}`}
          </p>
        </div>
      )}
    </section>
  );
}

export default App;