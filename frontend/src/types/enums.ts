export const ChatType = { Direct: 0, Group: 1 } as const
export type ChatType = (typeof ChatType)[keyof typeof ChatType]

export const MessageType = { Text: 0, Audio: 1, Image: 2 } as const
export type MessageType = (typeof MessageType)[keyof typeof MessageType]

export const ContactStatus = { Pending: 0, Accepted: 1, Blocked: 2 } as const
export type ContactStatus = (typeof ContactStatus)[keyof typeof ContactStatus]

export const ChatMemberRole = { Member: 0, Don: 1, Admin: 2 } as const
export type ChatMemberRole = (typeof ChatMemberRole)[keyof typeof ChatMemberRole]