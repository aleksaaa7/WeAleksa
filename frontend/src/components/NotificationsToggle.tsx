import { useEffect, useState } from 'react'
import {
    disablePush,
    enablePush,
    getCurrentSubscription,
    isPushSupported,
} from '../utils/push'
import { BellIcon } from './Icons'

function NotificationsToggle() {
  const [supported] = useState(isPushSupported)
  const [enabled, setEnabled] = useState(false)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    if (!supported) return
    getCurrentSubscription()
      .then((subscription) => setEnabled(subscription !== null))
      .catch(() => {})
  }, [supported])

  if (!supported) return null

  async function toggle() {
    setBusy(true)
    try {
      if (enabled) {
        await disablePush()
        setEnabled(false)
      } else {
        await enablePush()
        setEnabled(true)
      }
    } catch (err) {
      alert(err instanceof Error ? err.message : 'Something went wrong')
    } finally {
      setBusy(false)
    }
  }

  return (
    <button
      type="button"
      className={`icon-btn icon-plain${enabled ? ' bell-on' : ''}`}
      onClick={toggle}
      disabled={busy}
      aria-label={enabled ? 'Turn notifications off' : 'Turn notifications on'}
      title={enabled ? 'Notifications are on' : 'Turn notifications on'}
    >
      <BellIcon />
    </button>
  )
}

export default NotificationsToggle