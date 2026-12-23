export default function ProgressBar({ value, label = 'Kurs ilerlemesi' }) {
  return (
    <span className="progress" role="progressbar" aria-label={label} aria-valuenow={value} aria-valuemin={0} aria-valuemax={100}>
      <span style={{ width: `${value}%` }} />
    </span>
  )
}
