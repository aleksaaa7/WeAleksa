import { useMemo, useRef, useState } from 'react'
import { PauseIcon, PlayIcon } from './Icons'

const BARS = 28

function barHeights(seed: string): number[] {
  let h = 0
  for (const c of seed) h = (h * 31 + c.charCodeAt(0)) >>> 0
  return Array.from({ length: BARS }, () => {
    h = (h * 1664525 + 1013904223) >>> 0
    return 25 + (h % 75)
  })
}

function formatTime(totalSeconds: number): string {
  const s = Math.max(0, Math.round(totalSeconds))
  return `${Math.floor(s / 60)}:${(s % 60).toString().padStart(2, '0')}`
}

interface Props {
  src: string
  durationMs: number | null
  seed: string
}

function VoicePlayer({ src, durationMs, seed }: Props) {
  const audioRef = useRef<HTMLAudioElement>(null)
  const [playing, setPlaying] = useState(false)
  const [current, setCurrent] = useState(0)
  const heights = useMemo(() => barHeights(seed), [seed])

  const total = (durationMs ?? 0) / 1000
  const progress = total > 0 ? Math.min(1, current / total) : 0

  function toggle() {
    const audio = audioRef.current
    if (!audio) return
    if (playing) {
      audio.pause()
    } else {
      audio.play().catch(() => setPlaying(false))
    }
  }

  function seek(e: React.MouseEvent<HTMLDivElement>) {
    const audio = audioRef.current
    if (!audio || total <= 0) return
    const rect = e.currentTarget.getBoundingClientRect()
    const fraction = (e.clientX - rect.left) / rect.width
    audio.currentTime = Math.max(0, Math.min(1, fraction)) * total
    setCurrent(audio.currentTime)
  }

  return (
    <div className="voice-player">
      <audio
        ref={audioRef}
        src={src}
        preload="metadata"
        onPlay={() => setPlaying(true)}
        onPause={() => setPlaying(false)}
        onEnded={() => {
          setPlaying(false)
          setCurrent(0)
        }}
        onTimeUpdate={(e) => setCurrent(e.currentTarget.currentTime)}
      />

      <button
        type="button"
        className="voice-btn"
        onClick={(e) => {
          e.stopPropagation()
          toggle()
        }}
        aria-label={playing ? 'Pause' : 'Play'}
      >
        {playing ? <PauseIcon /> : <PlayIcon />}
      </button>

      <div className="voice-wave" onClick={(e) => { e.stopPropagation(); seek(e) }}>
        {heights.map((height, i) => (
          <span
            key={i}
            className={`voice-bar${i / BARS < progress ? ' done' : ''}`}
            style={{ height: `${height}%` }}
          />
        ))}
      </div>

      <span className="voice-time">
        {formatTime(playing || current > 0 ? current : total)}
      </span>
    </div>
  )
}

export default VoicePlayer